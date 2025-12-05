namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8659 =
    | Foo of Foo8658
    | Bar

[<RequireQualifiedAccess>]
module Foo8659 =
    let foo: Foo8659 = Foo8659.Foo Foo8658.foo

    let tryGetFoo (foo: Foo8659) : Foo8658 option =
        match foo with
        | Foo8659.Foo foo -> Some foo
        | Foo8659.Bar -> None
