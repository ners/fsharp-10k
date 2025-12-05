namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8315 =
    | Foo of Foo8314
    | Bar

[<RequireQualifiedAccess>]
module Foo8315 =
    let foo: Foo8315 = Foo8315.Foo Foo8314.foo

    let tryGetFoo (foo: Foo8315) : Foo8314 option =
        match foo with
        | Foo8315.Foo foo -> Some foo
        | Foo8315.Bar -> None
