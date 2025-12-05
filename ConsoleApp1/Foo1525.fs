namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1525 =
    | Foo of Foo1524
    | Bar

[<RequireQualifiedAccess>]
module Foo1525 =
    let foo: Foo1525 = Foo1525.Foo Foo1524.foo

    let tryGetFoo (foo: Foo1525) : Foo1524 option =
        match foo with
        | Foo1525.Foo foo -> Some foo
        | Foo1525.Bar -> None
