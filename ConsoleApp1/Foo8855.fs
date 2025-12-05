namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8855 =
    | Foo of Foo8854
    | Bar

[<RequireQualifiedAccess>]
module Foo8855 =
    let foo: Foo8855 = Foo8855.Foo Foo8854.foo

    let tryGetFoo (foo: Foo8855) : Foo8854 option =
        match foo with
        | Foo8855.Foo foo -> Some foo
        | Foo8855.Bar -> None
