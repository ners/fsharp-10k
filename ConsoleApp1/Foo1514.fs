namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1514 =
    | Foo of Foo1513
    | Bar

[<RequireQualifiedAccess>]
module Foo1514 =
    let foo: Foo1514 = Foo1514.Foo Foo1513.foo

    let tryGetFoo (foo: Foo1514) : Foo1513 option =
        match foo with
        | Foo1514.Foo foo -> Some foo
        | Foo1514.Bar -> None
