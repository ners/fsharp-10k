namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8120 =
    | Foo of Foo8119
    | Bar

[<RequireQualifiedAccess>]
module Foo8120 =
    let foo: Foo8120 = Foo8120.Foo Foo8119.foo

    let tryGetFoo (foo: Foo8120) : Foo8119 option =
        match foo with
        | Foo8120.Foo foo -> Some foo
        | Foo8120.Bar -> None
