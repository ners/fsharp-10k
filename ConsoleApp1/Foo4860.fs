namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4860 =
    | Foo of Foo4859
    | Bar

[<RequireQualifiedAccess>]
module Foo4860 =
    let foo: Foo4860 = Foo4860.Foo Foo4859.foo

    let tryGetFoo (foo: Foo4860) : Foo4859 option =
        match foo with
        | Foo4860.Foo foo -> Some foo
        | Foo4860.Bar -> None
