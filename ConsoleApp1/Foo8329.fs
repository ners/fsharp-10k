namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8329 =
    | Foo of Foo8328
    | Bar

[<RequireQualifiedAccess>]
module Foo8329 =
    let foo: Foo8329 = Foo8329.Foo Foo8328.foo

    let tryGetFoo (foo: Foo8329) : Foo8328 option =
        match foo with
        | Foo8329.Foo foo -> Some foo
        | Foo8329.Bar -> None
