namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1460 =
    | Foo of Foo1459
    | Bar

[<RequireQualifiedAccess>]
module Foo1460 =
    let foo: Foo1460 = Foo1460.Foo Foo1459.foo

    let tryGetFoo (foo: Foo1460) : Foo1459 option =
        match foo with
        | Foo1460.Foo foo -> Some foo
        | Foo1460.Bar -> None
