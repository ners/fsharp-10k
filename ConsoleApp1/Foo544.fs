namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo544 = Foo of Foo543 | Bar

[<RequireQualifiedAccess>]
module Foo544 =
    let foo: Foo544 = Foo544.Foo Foo543.foo
