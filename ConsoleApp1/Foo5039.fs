namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5039 =
    | Foo of Foo5038
    | Bar

[<RequireQualifiedAccess>]
module Foo5039 =
    let foo: Foo5039 = Foo5039.Foo Foo5038.foo

    let tryGetFoo (foo: Foo5039) : Foo5038 option =
        match foo with
        | Foo5039.Foo foo -> Some foo
        | Foo5039.Bar -> None
