namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1536 =
    | Foo of Foo1535
    | Bar

[<RequireQualifiedAccess>]
module Foo1536 =
    let foo: Foo1536 = Foo1536.Foo Foo1535.foo

    let tryGetFoo (foo: Foo1536) : Foo1535 option =
        match foo with
        | Foo1536.Foo foo -> Some foo
        | Foo1536.Bar -> None
