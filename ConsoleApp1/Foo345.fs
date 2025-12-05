namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo345 =
    | Foo of Foo344
    | Bar

[<RequireQualifiedAccess>]
module Foo345 =
    let foo: Foo345 = Foo345.Foo Foo344.foo

    let tryGetFoo (foo: Foo345) : Foo344 option =
        match foo with
        | Foo345.Foo foo -> Some foo
        | Foo345.Bar -> None
