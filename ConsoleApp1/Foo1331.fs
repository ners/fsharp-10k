namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1331 =
    | Foo of Foo1330
    | Bar

[<RequireQualifiedAccess>]
module Foo1331 =
    let foo: Foo1331 = Foo1331.Foo Foo1330.foo

    let tryGetFoo (foo: Foo1331) : Foo1330 option =
        match foo with
        | Foo1331.Foo foo -> Some foo
        | Foo1331.Bar -> None
