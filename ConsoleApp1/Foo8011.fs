namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8011 =
    | Foo of Foo8010
    | Bar

[<RequireQualifiedAccess>]
module Foo8011 =
    let foo: Foo8011 = Foo8011.Foo Foo8010.foo

    let tryGetFoo (foo: Foo8011) : Foo8010 option =
        match foo with
        | Foo8011.Foo foo -> Some foo
        | Foo8011.Bar -> None
