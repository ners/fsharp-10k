namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8609 = Foo of Foo8608 | Bar

[<RequireQualifiedAccess>]
module Foo8609 =
    let foo: Foo8609 = Foo8609.Foo Foo8608.foo
