namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8899 =
    | Foo of Foo8898
    | Bar

[<RequireQualifiedAccess>]
module Foo8899 =
    let foo: Foo8899 = Foo8899.Foo Foo8898.foo

    let tryGetFoo (foo: Foo8899) : Foo8898 option =
        match foo with
        | Foo8899.Foo foo -> Some foo
        | Foo8899.Bar -> None
