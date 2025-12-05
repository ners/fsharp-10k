namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8454 =
    | Foo of Foo8453
    | Bar

[<RequireQualifiedAccess>]
module Foo8454 =
    let foo: Foo8454 = Foo8454.Foo Foo8453.foo

    let tryGetFoo (foo: Foo8454) : Foo8453 option =
        match foo with
        | Foo8454.Foo foo -> Some foo
        | Foo8454.Bar -> None
