namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8494 =
    | Foo of Foo8493
    | Bar

[<RequireQualifiedAccess>]
module Foo8494 =
    let foo: Foo8494 = Foo8494.Foo Foo8493.foo

    let tryGetFoo (foo: Foo8494) : Foo8493 option =
        match foo with
        | Foo8494.Foo foo -> Some foo
        | Foo8494.Bar -> None
