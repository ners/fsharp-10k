namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8645 =
    | Foo of Foo8644
    | Bar

[<RequireQualifiedAccess>]
module Foo8645 =
    let foo: Foo8645 = Foo8645.Foo Foo8644.foo

    let tryGetFoo (foo: Foo8645) : Foo8644 option =
        match foo with
        | Foo8645.Foo foo -> Some foo
        | Foo8645.Bar -> None
