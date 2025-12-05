namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo187 =
    | Foo of Foo186
    | Bar

[<RequireQualifiedAccess>]
module Foo187 =
    let foo: Foo187 = Foo187.Foo Foo186.foo

    let tryGetFoo (foo: Foo187) : Foo186 option =
        match foo with
        | Foo187.Foo foo -> Some foo
        | Foo187.Bar -> None
