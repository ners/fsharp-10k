namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1922 =
    | Foo of Foo1921
    | Bar

[<RequireQualifiedAccess>]
module Foo1922 =
    let foo: Foo1922 = Foo1922.Foo Foo1921.foo

    let tryGetFoo (foo: Foo1922) : Foo1921 option =
        match foo with
        | Foo1922.Foo foo -> Some foo
        | Foo1922.Bar -> None
