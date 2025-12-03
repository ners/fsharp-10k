namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8966 = Foo of Foo8965 | Bar

[<RequireQualifiedAccess>]
module Foo8966 =
    let foo: Foo8966 = Foo8966.Foo Foo8965.foo
