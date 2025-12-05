namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8067 =
    | Foo of Foo8066
    | Bar

[<RequireQualifiedAccess>]
module Foo8067 =
    let foo: Foo8067 = Foo8067.Foo Foo8066.foo

    let tryGetFoo (foo: Foo8067) : Foo8066 option =
        match foo with
        | Foo8067.Foo foo -> Some foo
        | Foo8067.Bar -> None
