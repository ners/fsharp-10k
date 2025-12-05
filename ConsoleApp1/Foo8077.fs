namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8077 =
    | Foo of Foo8076
    | Bar

[<RequireQualifiedAccess>]
module Foo8077 =
    let foo: Foo8077 = Foo8077.Foo Foo8076.foo

    let tryGetFoo (foo: Foo8077) : Foo8076 option =
        match foo with
        | Foo8077.Foo foo -> Some foo
        | Foo8077.Bar -> None
