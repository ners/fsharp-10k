namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1921 =
    | Foo of Foo1920
    | Bar

[<RequireQualifiedAccess>]
module Foo1921 =
    let foo: Foo1921 = Foo1921.Foo Foo1920.foo

    let tryGetFoo (foo: Foo1921) : Foo1920 option =
        match foo with
        | Foo1921.Foo foo -> Some foo
        | Foo1921.Bar -> None
