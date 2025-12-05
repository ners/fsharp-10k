namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo134 =
    | Foo of Foo133
    | Bar

[<RequireQualifiedAccess>]
module Foo134 =
    let foo: Foo134 = Foo134.Foo Foo133.foo

    let tryGetFoo (foo: Foo134) : Foo133 option =
        match foo with
        | Foo134.Foo foo -> Some foo
        | Foo134.Bar -> None
