namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8012 =
    | Foo of Foo8011
    | Bar

[<RequireQualifiedAccess>]
module Foo8012 =
    let foo: Foo8012 = Foo8012.Foo Foo8011.foo

    let tryGetFoo (foo: Foo8012) : Foo8011 option =
        match foo with
        | Foo8012.Foo foo -> Some foo
        | Foo8012.Bar -> None
