namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4859 =
    | Foo of Foo4858
    | Bar

[<RequireQualifiedAccess>]
module Foo4859 =
    let foo: Foo4859 = Foo4859.Foo Foo4858.foo

    let tryGetFoo (foo: Foo4859) : Foo4858 option =
        match foo with
        | Foo4859.Foo foo -> Some foo
        | Foo4859.Bar -> None
