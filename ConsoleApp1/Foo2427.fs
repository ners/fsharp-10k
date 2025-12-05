namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2427 =
    | Foo of Foo2426
    | Bar

[<RequireQualifiedAccess>]
module Foo2427 =
    let foo: Foo2427 = Foo2427.Foo Foo2426.foo

    let tryGetFoo (foo: Foo2427) : Foo2426 option =
        match foo with
        | Foo2427.Foo foo -> Some foo
        | Foo2427.Bar -> None
