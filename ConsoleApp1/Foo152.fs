namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo152 =
    | Foo of Foo151
    | Bar

[<RequireQualifiedAccess>]
module Foo152 =
    let foo: Foo152 = Foo152.Foo Foo151.foo

    let tryGetFoo (foo: Foo152) : Foo151 option =
        match foo with
        | Foo152.Foo foo -> Some foo
        | Foo152.Bar -> None
