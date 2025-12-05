namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5029 =
    | Foo of Foo5028
    | Bar

[<RequireQualifiedAccess>]
module Foo5029 =
    let foo: Foo5029 = Foo5029.Foo Foo5028.foo

    let tryGetFoo (foo: Foo5029) : Foo5028 option =
        match foo with
        | Foo5029.Foo foo -> Some foo
        | Foo5029.Bar -> None
