namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8316 =
    | Foo of Foo8315
    | Bar

[<RequireQualifiedAccess>]
module Foo8316 =
    let foo: Foo8316 = Foo8316.Foo Foo8315.foo

    let tryGetFoo (foo: Foo8316) : Foo8315 option =
        match foo with
        | Foo8316.Foo foo -> Some foo
        | Foo8316.Bar -> None
