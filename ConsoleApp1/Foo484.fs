namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo484 =
    | Foo of Foo483
    | Bar

[<RequireQualifiedAccess>]
module Foo484 =
    let foo: Foo484 = Foo484.Foo Foo483.foo

    let tryGetFoo (foo: Foo484) : Foo483 option =
        match foo with
        | Foo484.Foo foo -> Some foo
        | Foo484.Bar -> None
