namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8219 = Foo of Foo8218 | Bar

[<RequireQualifiedAccess>]
module Foo8219 =
    let foo: Foo8219 = Foo8219.Foo Foo8218.foo
