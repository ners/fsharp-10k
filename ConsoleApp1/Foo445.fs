namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo445 =
    | Foo of Foo444
    | Bar

[<RequireQualifiedAccess>]
module Foo445 =
    let foo: Foo445 = Foo445.Foo Foo444.foo

    let tryGetFoo (foo: Foo445) : Foo444 option =
        match foo with
        | Foo445.Foo foo -> Some foo
        | Foo445.Bar -> None
