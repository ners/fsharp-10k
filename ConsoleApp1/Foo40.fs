namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo40 =
    | Foo of Foo39
    | Bar

[<RequireQualifiedAccess>]
module Foo40 =
    let foo: Foo40 = Foo40.Foo Foo39.foo

    let tryGetFoo (foo: Foo40) : Foo39 option =
        match foo with
        | Foo40.Foo foo -> Some foo
        | Foo40.Bar -> None
