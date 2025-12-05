namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8920 =
    | Foo of Foo8919
    | Bar

[<RequireQualifiedAccess>]
module Foo8920 =
    let foo: Foo8920 = Foo8920.Foo Foo8919.foo

    let tryGetFoo (foo: Foo8920) : Foo8919 option =
        match foo with
        | Foo8920.Foo foo -> Some foo
        | Foo8920.Bar -> None
