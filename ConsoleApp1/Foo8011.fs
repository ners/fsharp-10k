namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8011 = Foo of Foo8010 | Bar

[<RequireQualifiedAccess>]
module Foo8011 =
    let foo: Foo8011 = Foo8011.Foo Foo8010.foo
