namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1427 =
    | Foo of Foo1426
    | Bar

[<RequireQualifiedAccess>]
module Foo1427 =
    let foo: Foo1427 = Foo1427.Foo Foo1426.foo

    let tryGetFoo (foo: Foo1427) : Foo1426 option =
        match foo with
        | Foo1427.Foo foo -> Some foo
        | Foo1427.Bar -> None
