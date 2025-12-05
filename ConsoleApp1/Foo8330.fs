namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8330 =
    | Foo of Foo8329
    | Bar

[<RequireQualifiedAccess>]
module Foo8330 =
    let foo: Foo8330 = Foo8330.Foo Foo8329.foo

    let tryGetFoo (foo: Foo8330) : Foo8329 option =
        match foo with
        | Foo8330.Foo foo -> Some foo
        | Foo8330.Bar -> None
