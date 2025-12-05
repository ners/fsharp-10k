namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo319 =
    | Foo of Foo318
    | Bar

[<RequireQualifiedAccess>]
module Foo319 =
    let foo: Foo319 = Foo319.Foo Foo318.foo

    let tryGetFoo (foo: Foo319) : Foo318 option =
        match foo with
        | Foo319.Foo foo -> Some foo
        | Foo319.Bar -> None
