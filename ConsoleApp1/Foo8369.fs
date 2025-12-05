namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8369 =
    | Foo of Foo8368
    | Bar

[<RequireQualifiedAccess>]
module Foo8369 =
    let foo: Foo8369 = Foo8369.Foo Foo8368.foo

    let tryGetFoo (foo: Foo8369) : Foo8368 option =
        match foo with
        | Foo8369.Foo foo -> Some foo
        | Foo8369.Bar -> None
