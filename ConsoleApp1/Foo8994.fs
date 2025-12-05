namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8994 =
    | Foo of Foo8993
    | Bar

[<RequireQualifiedAccess>]
module Foo8994 =
    let foo: Foo8994 = Foo8994.Foo Foo8993.foo

    let tryGetFoo (foo: Foo8994) : Foo8993 option =
        match foo with
        | Foo8994.Foo foo -> Some foo
        | Foo8994.Bar -> None
