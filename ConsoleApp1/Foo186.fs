namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo186 =
    | Foo of Foo185
    | Bar

[<RequireQualifiedAccess>]
module Foo186 =
    let foo: Foo186 = Foo186.Foo Foo185.foo

    let tryGetFoo (foo: Foo186) : Foo185 option =
        match foo with
        | Foo186.Foo foo -> Some foo
        | Foo186.Bar -> None
