namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8173 =
    | Foo of Foo8172
    | Bar

[<RequireQualifiedAccess>]
module Foo8173 =
    let foo: Foo8173 = Foo8173.Foo Foo8172.foo

    let tryGetFoo (foo: Foo8173) : Foo8172 option =
        match foo with
        | Foo8173.Foo foo -> Some foo
        | Foo8173.Bar -> None
