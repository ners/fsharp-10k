namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8339 =
    | Foo of Foo8338
    | Bar

[<RequireQualifiedAccess>]
module Foo8339 =
    let foo: Foo8339 = Foo8339.Foo Foo8338.foo

    let tryGetFoo (foo: Foo8339) : Foo8338 option =
        match foo with
        | Foo8339.Foo foo -> Some foo
        | Foo8339.Bar -> None
