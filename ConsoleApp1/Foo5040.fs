namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5040 =
    | Foo of Foo5039
    | Bar

[<RequireQualifiedAccess>]
module Foo5040 =
    let foo: Foo5040 = Foo5040.Foo Foo5039.foo

    let tryGetFoo (foo: Foo5040) : Foo5039 option =
        match foo with
        | Foo5040.Foo foo -> Some foo
        | Foo5040.Bar -> None
