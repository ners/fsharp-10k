namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5450 =
    | Foo of Foo5449
    | Bar

[<RequireQualifiedAccess>]
module Foo5450 =
    let foo: Foo5450 = Foo5450.Foo Foo5449.foo

    let tryGetFoo (foo: Foo5450) : Foo5449 option =
        match foo with
        | Foo5450.Foo foo -> Some foo
        | Foo5450.Bar -> None
