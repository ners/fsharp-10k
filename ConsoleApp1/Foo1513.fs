namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1513 =
    | Foo of Foo1512
    | Bar

[<RequireQualifiedAccess>]
module Foo1513 =
    let foo: Foo1513 = Foo1513.Foo Foo1512.foo

    let tryGetFoo (foo: Foo1513) : Foo1512 option =
        match foo with
        | Foo1513.Foo foo -> Some foo
        | Foo1513.Bar -> None
