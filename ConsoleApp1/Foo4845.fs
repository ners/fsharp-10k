namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4845 =
    | Foo of Foo4844
    | Bar

[<RequireQualifiedAccess>]
module Foo4845 =
    let foo: Foo4845 = Foo4845.Foo Foo4844.foo

    let tryGetFoo (foo: Foo4845) : Foo4844 option =
        match foo with
        | Foo4845.Foo foo -> Some foo
        | Foo4845.Bar -> None
