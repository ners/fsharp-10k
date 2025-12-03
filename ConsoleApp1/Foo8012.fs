namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8012 = Foo of Foo8011 | Bar

[<RequireQualifiedAccess>]
module Foo8012 =
    let foo: Foo8012 = Foo8012.Foo Foo8011.foo
