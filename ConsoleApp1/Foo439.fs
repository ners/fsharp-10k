namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo439 =
    | Foo of Foo438
    | Bar

[<RequireQualifiedAccess>]
module Foo439 =
    let foo: Foo439 = Foo439.Foo Foo438.foo

    let tryGetFoo (foo: Foo439) : Foo438 option =
        match foo with
        | Foo439.Foo foo -> Some foo
        | Foo439.Bar -> None
