namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2717 =
    | Foo of Foo2716
    | Bar

[<RequireQualifiedAccess>]
module Foo2717 =
    let foo: Foo2717 = Foo2717.Foo Foo2716.foo

    let tryGetFoo (foo: Foo2717) : Foo2716 option =
        match foo with
        | Foo2717.Foo foo -> Some foo
        | Foo2717.Bar -> None
