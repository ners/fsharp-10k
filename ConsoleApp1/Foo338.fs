namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo338 =
    | Foo of Foo337
    | Bar

[<RequireQualifiedAccess>]
module Foo338 =
    let foo: Foo338 = Foo338.Foo Foo337.foo

    let tryGetFoo (foo: Foo338) : Foo337 option =
        match foo with
        | Foo338.Foo foo -> Some foo
        | Foo338.Bar -> None
