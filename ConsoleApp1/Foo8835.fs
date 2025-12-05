namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8835 =
    | Foo of Foo8834
    | Bar

[<RequireQualifiedAccess>]
module Foo8835 =
    let foo: Foo8835 = Foo8835.Foo Foo8834.foo

    let tryGetFoo (foo: Foo8835) : Foo8834 option =
        match foo with
        | Foo8835.Foo foo -> Some foo
        | Foo8835.Bar -> None
