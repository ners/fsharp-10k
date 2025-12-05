namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8293 =
    | Foo of Foo8292
    | Bar

[<RequireQualifiedAccess>]
module Foo8293 =
    let foo: Foo8293 = Foo8293.Foo Foo8292.foo

    let tryGetFoo (foo: Foo8293) : Foo8292 option =
        match foo with
        | Foo8293.Foo foo -> Some foo
        | Foo8293.Bar -> None
