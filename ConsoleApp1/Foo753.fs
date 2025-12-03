namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo753 = Foo of Foo752 | Bar

[<RequireQualifiedAccess>]
module Foo753 =
    let foo: Foo753 = Foo753.Foo Foo752.foo
