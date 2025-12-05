namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8338 =
    | Foo of Foo8337
    | Bar

[<RequireQualifiedAccess>]
module Foo8338 =
    let foo: Foo8338 = Foo8338.Foo Foo8337.foo

    let tryGetFoo (foo: Foo8338) : Foo8337 option =
        match foo with
        | Foo8338.Foo foo -> Some foo
        | Foo8338.Bar -> None
