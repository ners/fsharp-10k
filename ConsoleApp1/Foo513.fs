namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo513 =
    | Foo of Foo512
    | Bar

[<RequireQualifiedAccess>]
module Foo513 =
    let foo: Foo513 = Foo513.Foo Foo512.foo

    let tryGetFoo (foo: Foo513) : Foo512 option =
        match foo with
        | Foo513.Foo foo -> Some foo
        | Foo513.Bar -> None
