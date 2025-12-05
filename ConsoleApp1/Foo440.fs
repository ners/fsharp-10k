namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo440 =
    | Foo of Foo439
    | Bar

[<RequireQualifiedAccess>]
module Foo440 =
    let foo: Foo440 = Foo440.Foo Foo439.foo

    let tryGetFoo (foo: Foo440) : Foo439 option =
        match foo with
        | Foo440.Foo foo -> Some foo
        | Foo440.Bar -> None
