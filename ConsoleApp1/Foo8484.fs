namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8484 =
    | Foo of Foo8483
    | Bar

[<RequireQualifiedAccess>]
module Foo8484 =
    let foo: Foo8484 = Foo8484.Foo Foo8483.foo

    let tryGetFoo (foo: Foo8484) : Foo8483 option =
        match foo with
        | Foo8484.Foo foo -> Some foo
        | Foo8484.Bar -> None
