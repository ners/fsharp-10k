namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8995 =
    | Foo of Foo8994
    | Bar

[<RequireQualifiedAccess>]
module Foo8995 =
    let foo: Foo8995 = Foo8995.Foo Foo8994.foo

    let tryGetFoo (foo: Foo8995) : Foo8994 option =
        match foo with
        | Foo8995.Foo foo -> Some foo
        | Foo8995.Bar -> None
