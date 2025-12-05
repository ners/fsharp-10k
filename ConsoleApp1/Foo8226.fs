namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8226 =
    | Foo of Foo8225
    | Bar

[<RequireQualifiedAccess>]
module Foo8226 =
    let foo: Foo8226 = Foo8226.Foo Foo8225.foo

    let tryGetFoo (foo: Foo8226) : Foo8225 option =
        match foo with
        | Foo8226.Foo foo -> Some foo
        | Foo8226.Bar -> None
